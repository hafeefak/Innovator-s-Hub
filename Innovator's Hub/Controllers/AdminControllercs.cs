using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.DTOs.Admin;
using Innovator_s_Hub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Innovator_s_Hub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

    
        [HttpGet("users")]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetAllUsers()
        {
            var response = await _adminService.GetAllUsersAsync();
            return Ok(response);
        }

      
        [HttpPut("users/{userId}/toggle-block")]
        public async Task<ActionResult<ApiResponse<UserDto>>> ToggleBlockUser(int userId)
        {
            var response = await _adminService.ToggleBlockUserAsync(userId);
            return Ok(response);
        }

      
        [HttpGet("ideas")]
        public async Task<ActionResult<ApiResponse<IEnumerable<IdeaModerationDto>>>> GetAllIdeas()
        {
            var response = await _adminService.GetAllIdeasAsync();
            return Ok(response);
        }


        [HttpPut("ideas/{ideaId}/approve")]
        public async Task<ActionResult<ApiResponse<IdeaModerationDto>>> ApproveIdea(int ideaId)
        {
            var response = await _adminService.ApproveIdeaAsync(ideaId);
            return Ok(response);
        }

      
        [HttpPut("ideas/{ideaId}/reject")]
        public async Task<ActionResult<ApiResponse<IdeaModerationDto>>> RejectIdea(int ideaId)
        {
            var response = await _adminService.RejectIdeaAsync(ideaId);
            return Ok(response);
        }
    }
}
