using Microsoft.AspNetCore.Mvc;
using Services.Identity.Interfaces;
using BusinessObjects.Identity;
using System.Collections.Generic;

using Microsoft.AspNetCore.Authorization;
using SmartStockWebAPI.Common.Responses;

namespace SmartStockWebAPI.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _service;

        public PermissionsController(IPermissionService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var permissions = _service.GetAll();
            return Ok(ApiResponse<object>.Ok(permissions));
        }
    }
}
