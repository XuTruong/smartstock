using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartStockWebAPI.Common.Constants;
using SmartStockWebAPI.Common.Responses;
using SmartStockWebAPI.DTOs.Auth;
using Services.Identity.Interfaces;
using SmartStockWebAPI.Security;
using BusinessObjects.Exceptions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using FluentValidation;
using Services.Identity.Interfaces;
using SmartStockWebAPI.Security;
using BusinessObjects.Exceptions;

namespace SmartStockWebAPI.Controllers.Identity
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly IUserService _userService;
        private readonly IValidator<UpdateProfileRequestDTO> _updateProfileValidator;
        private readonly IValidator<ChangePasswordRequestDTO> _changePasswordValidator;

        public AuthController(
            IAuthService authService, 
            IJwtService jwtService, 
            IUserService userService,
            IValidator<UpdateProfileRequestDTO> updateProfileValidator,
            IValidator<ChangePasswordRequestDTO> changePasswordValidator)
        {
            _authService = authService;
            _jwtService = jwtService;
            _userService = userService;
            _updateProfileValidator = updateProfileValidator;
            _changePasswordValidator = changePasswordValidator;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                // Map to DTO
                var responseDto = _authService.Login<UserResponseDTO>(request.Email, request.Password);
                
                // Generate and attach token
                responseDto.Token = _jwtService.GenerateToken(responseDto);

                return Ok(ApiResponse<UserResponseDTO>.Ok(responseDto, "Login successful"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, SystemMessages.VALIDATION_FAILED, ex.Message));
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(ApiResponse<object>.Ok(null, "Logout successful"));
        }

        [HttpGet("profile")]
        [Authorize]
        public IActionResult GetProfile()
        {
            try
            {
                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                {
                    return Unauthorized();
                }

                var user = _userService.GetAll().Include(u => u.Role).FirstOrDefault(u => u.UserID == userId);
                if (user == null) return NotFound();

                var profileDto = new UserProfileResponseDTO
                {
                    UserId = user.UserID,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    AvatarUrl = user.AvatarUrl,
                    RoleName = user.Role?.RoleName,
                    Status = user.Status.ToString()
                };

                return Ok(ApiResponse<UserProfileResponseDTO>.Ok(profileDto, "Get profile successful"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, SystemMessages.VALIDATION_FAILED, ex.Message));
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public IActionResult UpdateProfile([FromBody] UpdateProfileRequestDTO request)
        {
            var validationResult = _updateProfileValidator.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                {
                    return Unauthorized();
                }

                _userService.UpdateProfile(userId, request.FullName, request.Phone, request.AvatarUrl);

                return Ok(ApiResponse<object>.Ok(null, "Profile updated successfully"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, SystemMessages.VALIDATION_FAILED, ex.Message));
            }
        }

        [HttpPut("change-password")]
        [Authorize]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequestDTO request)
        {
            var validationResult = _changePasswordValidator.Validate(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdStr, out int userId))
                {
                    return Unauthorized();
                }

                _userService.ChangePassword(userId, request.OldPassword, request.NewPassword);

                return Ok(ApiResponse<object>.Ok(null, "Password changed successfully"));
            }
            catch (BusinessException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, SystemMessages.VALIDATION_FAILED, ex.Message));
            }
        }
    }
}
