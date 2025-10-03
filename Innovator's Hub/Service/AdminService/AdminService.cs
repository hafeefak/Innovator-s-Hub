using AutoMapper;
using Innovator_s_Hub.Data;
using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.DTOs.Admin;
using Innovator_s_Hub.Models;
using Microsoft.EntityFrameworkCore;

namespace Innovator_s_Hub.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AdminService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            return ApiResponse<IEnumerable<UserDto>>.SuccessResponse(_mapper.Map<IEnumerable<UserDto>>(users));
        }

        public async Task<ApiResponse<UserDto>> ToggleBlockUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return ApiResponse<UserDto>.FailResponse("User not found");

            user.IsBlocked = !user.IsBlocked;
            await _context.SaveChangesAsync();

            return ApiResponse<UserDto>.SuccessResponse(
                _mapper.Map<UserDto>(user),
                user.IsBlocked ? "User blocked" : "User unblocked"
            );
        }

        public async Task<ApiResponse<IEnumerable<IdeaModerationDto>>> GetAllIdeasAsync()
        {
            var ideas = await _context.Ideas.ToListAsync();
            return ApiResponse<IEnumerable<IdeaModerationDto>>.SuccessResponse(
                _mapper.Map<IEnumerable<IdeaModerationDto>>(ideas)
            );
        }

        public async Task<ApiResponse<IdeaModerationDto>> ApproveIdeaAsync(int ideaId)
        {
            var idea = await _context.Ideas.FindAsync(ideaId);
            if (idea == null)
                return ApiResponse<IdeaModerationDto>.FailResponse("Idea not found");

            idea.Status = "Approved";
            await _context.SaveChangesAsync();

            return ApiResponse<IdeaModerationDto>.SuccessResponse(
                _mapper.Map<IdeaModerationDto>(idea),
                "Idea approved"
            );
        }

        public async Task<ApiResponse<IdeaModerationDto>> RejectIdeaAsync(int ideaId)
        {
            var idea = await _context.Ideas.FindAsync(ideaId);
            if (idea == null)
                return ApiResponse<IdeaModerationDto>.FailResponse("Idea not found");

            idea.Status = "Rejected";
            await _context.SaveChangesAsync();

            return ApiResponse<IdeaModerationDto>.SuccessResponse(
                _mapper.Map<IdeaModerationDto>(idea),
                "Idea rejected"
            );
        }
    }
}
