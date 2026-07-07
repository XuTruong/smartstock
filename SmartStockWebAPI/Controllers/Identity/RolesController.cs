using Microsoft.AspNetCore.Mvc;
using Services.Identity.Interfaces;
using BusinessObjects.Identity;
using System.Collections.Generic;
using System.Linq;

using Microsoft.AspNetCore.Authorization;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.DTOs.Identity;
using FluentValidation;

namespace SmartStockWebAPI.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;
        private readonly IValidator<RoleCreateDTO> _createValidator;

        public RolesController(IRoleService service, IValidator<RoleCreateDTO> createValidator)
        {
            _service = service;
            _createValidator = createValidator;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var roles = _service.GetAll();
            return Ok(ApiResponse<object>.Ok(roles));
        }

        [HttpPost]
        public IActionResult Post([FromBody] RoleCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            _service.CreateRoleWithPermissions(dto.RoleName, dto.Description, dto.PermissionIds);
            return Ok(ApiResponse<object>.Ok(null, "Role created successfully"));
        }

        [HttpGet("{id}/permissions")]
        public IActionResult GetPermissions(int id, [FromServices] IRolePermissionService rolePermissionService)
        {
            var permissions = rolePermissionService.GetAll().Where(rp => rp.RoleID == id).ToList();
            return Ok(ApiResponse<object>.Ok(permissions));
        }

        [HttpPut("{id}/permissions")]
        public IActionResult UpdatePermissions(int id, [FromBody] RolePermissionsUpdateDTO dto, [FromServices] IRolePermissionService rolePermissionService, [FromServices] IValidator<RolePermissionsUpdateDTO> updateValidator)
        {
            var validationResult = updateValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            rolePermissionService.UpdateRolePermissions(id, dto.PermissionIds);
            return Ok(ApiResponse<object>.Ok(null, "Role permissions updated successfully"));
        }
    }
}
