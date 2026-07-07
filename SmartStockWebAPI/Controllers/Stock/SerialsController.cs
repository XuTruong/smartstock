using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Stock.Interfaces;
using BusinessObjects.Stock;
using System.Collections.Generic;
using Microsoft.AspNetCore.OData.Query;
using SmartStockWebAPI.DTOs.Stock.Response;
using AutoMapper;
using AutoMapper.QueryableExtensions;

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Stock.Enums;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace SmartStockWebAPI.Controllers.Stock
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SerialsController : ODataController
    {
        private readonly ISerialService _service;
        private readonly IStockBalanceService _stockBalanceService;
        private readonly IMapper _mapper;

        public SerialsController(ISerialService service, IStockBalanceService stockBalanceService, IMapper mapper)
        {
            _service = service;
            _stockBalanceService = stockBalanceService;
            _mapper = mapper;
        }

        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            var query = _service.GetAll().ProjectTo<SerialResponseDTO>(_mapper.ConfigurationProvider);
            return Ok(query);
        }

        [HttpGet("auto-fifo")]
        public IActionResult GetAutoFifo([FromQuery] int variantId, [FromQuery] int locationId, [FromQuery] int qty, [FromQuery] int? batchId)
        {
            if (qty <= 0) return Ok(new List<SerialResponseDTO>());

            var allocations = new List<Serial>();
            int remainingQty = qty;

            var balancesQuery = _stockBalanceService.GetAll()
                .Where(b => b.VariantID == variantId && b.LocationID == locationId && b.Quantity > 0)
                .Include(b => b.Batch)
                .AsQueryable();

            if (batchId.HasValue && batchId.Value > 0)
            {
                balancesQuery = balancesQuery.Where(b => b.BatchID == batchId.Value);
            }

            var balances = balancesQuery.ToList()
                .OrderBy(b => b.Batch?.ReceivedDate ?? DateTime.MaxValue)
                .ToList();

            foreach (var balance in balances)
            {
                if (remainingQty <= 0) break;

                int allocateQty = Math.Min(balance.Quantity, remainingQty);

                var serials = _service.GetAll()
                    .Where(s => s.VariantID == variantId && s.BatchID == balance.BatchID && s.Status == SerialStatus.AVAILABLE)
                    .OrderBy(s => s.ReceivedDate)
                    .Take(allocateQty)
                    .ToList();

                allocations.AddRange(serials);
                remainingQty -= serials.Count;
            }

            var result = _mapper.Map<List<SerialResponseDTO>>(allocations);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public ActionResult<Serial> Get(int id)
        {
            var entity = _service.GetById(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Serial entity)
        {
            _service.Add(entity);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Serial entity)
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

        [HttpGet("available")]
        public IActionResult GetAvailableSerials([FromQuery] int variantId, [FromQuery] int locationId, [FromQuery] int? batchId)
        {
            var query = _service.GetAll()
                .Where(s => s.VariantID == variantId && s.LocationID == locationId && s.Status == SerialStatus.AVAILABLE);

            if (batchId.HasValue && batchId.Value > 0)
            {
                query = query.Where(s => s.BatchID == batchId.Value);
            }

            var result = query.Select(s => s.SerialNumber).ToList();
            return Ok(result);
        }
    }
}
