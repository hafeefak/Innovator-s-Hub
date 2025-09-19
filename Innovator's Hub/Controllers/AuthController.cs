using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.Services;
using Microsoft.AspNetCore.Mvc;

namespace Innovator_s_Hub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            try
            {
                var res = await _auth.RegisterAsync(dto);
                return Ok(ApiResponse<string>.SuccessResponse("User registered successfully. Please login to continue."));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<string>.FailResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.FailResponse("An error occurred: " + ex.Message));
            }
        }

    
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            try
            {
                var res = await _auth.LoginAsync(dto);
                return Ok(ApiResponse<UserResponseDto>.SuccessResponse(res, "Login successful."));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ApiResponse<UserResponseDto>.FailResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<UserResponseDto>.FailResponse("An error occurred: " + ex.Message));
            }
        }
    }
}
