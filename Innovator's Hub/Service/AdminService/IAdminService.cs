using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.DTOs.Admin;

namespace Innovator_s_Hub.Services
{
    public interface IAdminService
    {
        Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync();
        Task<ApiResponse<UserDto>> ToggleBlockUserAsync(int userId);
        Task<ApiResponse<IEnumerable<IdeaModerationDto>>> GetAllIdeasAsync();
        Task<ApiResponse<IdeaModerationDto>> ApproveIdeaAsync(int ideaId);
        Task<ApiResponse<IdeaModerationDto>> RejectIdeaAsync(int ideaId);
    }
}
