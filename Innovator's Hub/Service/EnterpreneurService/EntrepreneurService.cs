using AutoMapper;
using Innovator_s_Hub.Data;
using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.Models;
using Microsoft.EntityFrameworkCore;

namespace Innovator_s_Hub.Services
{
    public class EntrepreneurService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public EntrepreneurService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // Create Idea
        public async Task<ApiResponse<IdeaResponseDto>> CreateIdeaAsync(int userId, IdeaCreateDto dto)
        {
            var idea = _mapper.Map<Idea>(dto);
            idea.UserId = userId;
            idea.Status = "Pending";

            _context.Ideas.Add(idea);
            await _context.SaveChangesAsync();

            return ApiResponse<IdeaResponseDto>.SuccessResponse(
                _mapper.Map<IdeaResponseDto>(idea),
                "Idea created successfully"
            );
        }

        // Get All My Ideas
        public async Task<ApiResponse<IEnumerable<IdeaResponseDto>>> GetMyIdeasAsync(int userId)
        {
            var ideas = await _context.Ideas.Where(i => i.UserId == userId).ToListAsync();
            return ApiResponse<IEnumerable<IdeaResponseDto>>.SuccessResponse(
                _mapper.Map<IEnumerable<IdeaResponseDto>>(ideas)
            );
        }

        // Get Idea by ID
        public async Task<ApiResponse<IdeaResponseDto>> GetIdeaByIdAsync(int userId, int ideaId)
        {
            var idea = await _context.Ideas.FirstOrDefaultAsync(i => i.Id == ideaId && i.UserId == userId);
            if (idea == null)
                return ApiResponse<IdeaResponseDto>.FailResponse("Idea not found");

            return ApiResponse<IdeaResponseDto>.SuccessResponse(_mapper.Map<IdeaResponseDto>(idea));
        }

        // Update Idea
        public async Task<ApiResponse<IdeaResponseDto>> UpdateIdeaAsync(int userId, int ideaId, IdeaUpdateDto dto)
        {
            var idea = await _context.Ideas.FirstOrDefaultAsync(i => i.Id == ideaId && i.UserId == userId);
            if (idea == null)
                return ApiResponse<IdeaResponseDto>.FailResponse("Idea not found");

            if (idea.Status == "Approved")
                return ApiResponse<IdeaResponseDto>.FailResponse("Cannot update an approved idea");

            _mapper.Map(dto, idea);
            await _context.SaveChangesAsync();

            return ApiResponse<IdeaResponseDto>.SuccessResponse(
                _mapper.Map<IdeaResponseDto>(idea),
                "Idea updated successfully"
            );
        }

        // Delete Idea
        public async Task<ApiResponse<string>> DeleteIdeaAsync(int userId, int ideaId)
        {
            var idea = await _context.Ideas.FirstOrDefaultAsync(i => i.Id == ideaId && i.UserId == userId);
            if (idea == null)
                return ApiResponse<string>.FailResponse("Idea not found");

            _context.Ideas.Remove(idea);
            await _context.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("Idea deleted successfully");
        }
    }
}
