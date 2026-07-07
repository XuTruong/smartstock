using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Identity.Interfaces;
using BusinessObjects.Identity;
using System.Collections.Generic;

using System.Linq;
using Microsoft.EntityFrameworkCore;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.DTOs.Identity;
using FluentValidation;
using Microsoft.AspNetCore.OData.Query;
using BusinessObjects.Exceptions;

namespace SmartStockWebAPI.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly IValidator<UserCreateDTO> _createValidator;
        private readonly IValidator<UserUpdateDTO> _updateValidator;

        public UsersController(
            IUserService service,
            IValidator<UserCreateDTO> createValidator,
            IValidator<UserUpdateDTO> updateValidator)
        {
            _service = service;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [EnableQuery]
        public IActionResult Get()
        {
            var query = _service.GetAll().Include(u => u.Role).Select(u => new UserListResponseDTO
            {
                UserID = u.UserID,
                Email = u.Email,
                AvatarUrl = u.AvatarUrl,
                FullName = u.FullName,
                Phone = u.Phone,
                RoleID = u.RoleID,
                RoleName = u.Role != null ? u.Role.RoleName : string.Empty,
                Status = (int)u.Status,
                CreatedAt = u.CreatedAt
            });
            return Ok(query);
        }

        [HttpGet("approvers")]
        [AllowAnonymous] // Maybe needs checking if this should be Admin only or more broad. Leaving as is.
        public ActionResult<IEnumerable<object>> GetApprovers()
        {
            var approvers = _service.GetAll()
                .Include(u => u.Role)
                .Where(u => u.Role.RoleName == "Manager" && u.Status == BusinessObjects.Identity.Enums.UserStatus.ACTIVE)
                .Select(u => new
                {
                    UserID = u.UserID,
                    FullName = u.FullName
                })
                .ToList();
            return Ok(approvers);
        }

        [HttpPost]
        public IActionResult Post([FromBody] UserCreateDTO dto)
        {
            var validationResult = _createValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            var newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                AvatarUrl = dto.AvatarUrl,
                Phone = dto.Phone,
                RoleID = dto.RoleId
            };

            try
            {
                _service.CreateUser(newUser, dto.Password);
                return Ok(ApiResponse<object>.Ok(null, "Tạo người dùng thành công"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", ex.Message));
            }
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UserUpdateDTO dto)
        {
            var validationResult = _updateValidator.Validate(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage });
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", errors));
            }

            int currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            
            try
            {
                _service.UpdateUserAdmin(currentUserId, id, dto.FullName, dto.Phone, dto.RoleId, dto.Status, dto.AvatarUrl);
                return Ok(ApiResponse<object>.Ok(null, "Cập nhật người dùng thành công"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, "Validation failed", ex.Message));
            }
        }
    }
}
