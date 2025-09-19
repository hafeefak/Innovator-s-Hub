using AutoMapper;
using Innovator_s_Hub.Data;
using Innovator_s_Hub.DTOs;
using Innovator_s_Hub.Models;
using InnovatorsHub.Dto;
using Microsoft.EntityFrameworkCore;

namespace Innovator_s_Hub.Services
{
    public class InvestorService : IInvestorService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public InvestorService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

      
        public async Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetAllIdeasAsync(int investorId)
        {
            var ideas = await _db.Ideas
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Likes)
                .Include(i => i.Saves)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<List<InvestorIdeaDto>>(ideas);

           
            foreach (var dto in dtos)
            {
                dto.IsLiked = await _db.Likes.AnyAsync(l => l.IdeaId == dto.Id && l.InvestorId == investorId);
                dto.IsSaved = await _db.Saves.AnyAsync(s => s.IdeaId == dto.Id && s.InvestorId == investorId);
            }

            return ApiResponse<IEnumerable<InvestorIdeaDto>>.SuccessResponse(dtos, "Ideas fetched successfully");
        }

        public async Task<ApiResponse<InvestorIdeaDto>> GetIdeaByIdAsync(int investorId, int ideaId)
        {
            var idea = await _db.Ideas
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Likes)
                .Include(i => i.Saves)
                .FirstOrDefaultAsync(i => i.Id == ideaId);

            if (idea == null)
                return ApiResponse<InvestorIdeaDto>.FailResponse("Idea not found");

            var dto = _mapper.Map<InvestorIdeaDto>(idea);
            dto.IsLiked = await _db.Likes.AnyAsync(l => l.IdeaId == ideaId && l.InvestorId == investorId);
            dto.IsSaved = await _db.Saves.AnyAsync(s => s.IdeaId == ideaId && s.InvestorId == investorId);

            return ApiResponse<InvestorIdeaDto>.SuccessResponse(dto, "Idea fetched successfully");
        }

      
        public async Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetLikedIdeasAsync(int investorId)
        {
            var likedIdeas = await _db.Likes
                .AsNoTracking()
                .Where(l => l.InvestorId == investorId)
                .Include(l => l.Idea)
                    .ThenInclude(i => i.User)
                .Select(l => l.Idea)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<List<InvestorIdeaDto>>(likedIdeas);
            foreach (var dto in dtos)
            {
                dto.IsLiked = true;
                dto.IsSaved = await _db.Saves.AnyAsync(s => s.IdeaId == dto.Id && s.InvestorId == investorId);
            }

            return ApiResponse<IEnumerable<InvestorIdeaDto>>.SuccessResponse(dtos, "Liked ideas fetched");
        }


        public async Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetSavedIdeasAsync(int investorId)
        {
            var savedIdeas = await _db.Saves
                .AsNoTracking()
                .Where(s => s.InvestorId == investorId)
                .Include(s => s.Idea)
                    .ThenInclude(i => i.User)
                .Select(s => s.Idea)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<List<InvestorIdeaDto>>(savedIdeas);
            foreach (var dto in dtos)
            {
                dto.IsSaved = true;
                dto.IsLiked = await _db.Likes.AnyAsync(l => l.IdeaId == dto.Id && l.InvestorId == investorId);
            }

            return ApiResponse<IEnumerable<InvestorIdeaDto>>.SuccessResponse(dtos, "Saved ideas fetched");
        }

        public async Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> SearchIdeasByCategoryAsync(int investorId, string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return ApiResponse<IEnumerable<InvestorIdeaDto>>.FailResponse("Category is required");

            var ideas = await _db.Ideas
                .AsNoTracking()
                .Include(i => i.User)
                .Include(i => i.Likes)
                .Include(i => i.Saves)
                .Where(i => i.Category.Contains(category))
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            var dtos = _mapper.Map<List<InvestorIdeaDto>>(ideas);
            foreach (var dto in dtos)
            {
                dto.IsLiked = await _db.Likes.AnyAsync(l => l.IdeaId == dto.Id && l.InvestorId == investorId);
                dto.IsSaved = await _db.Saves.AnyAsync(s => s.IdeaId == dto.Id && s.InvestorId == investorId);
            }

            return ApiResponse<IEnumerable<InvestorIdeaDto>>.SuccessResponse(dtos, "Ideas fetched by category");
        }

      
        public async Task<ApiResponse<bool>> LikeIdeaAsync(int investorId, int ideaId)
        {
            var ideaExists = await _db.Ideas.AnyAsync(i => i.Id == ideaId);
            if (!ideaExists) return ApiResponse<bool>.FailResponse("Idea not found");

            var already = await _db.Likes.AnyAsync(l => l.IdeaId == ideaId && l.InvestorId == investorId);
            if (already) return ApiResponse<bool>.FailResponse("Idea already liked");

            _db.Likes.Add(new Like { IdeaId = ideaId, InvestorId = investorId });
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Idea liked successfully");
        }

        public async Task<ApiResponse<bool>> UnlikeIdeaAsync(int investorId, int ideaId)
        {
            var like = await _db.Likes.FirstOrDefaultAsync(l => l.IdeaId == ideaId && l.InvestorId == investorId);
            if (like == null) return ApiResponse<bool>.FailResponse("Like not found");

            _db.Likes.Remove(like);
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Idea unliked successfully");
        }

        public async Task<ApiResponse<bool>> SaveIdeaAsync(int investorId, int ideaId)
        {
            var ideaExists = await _db.Ideas.AnyAsync(i => i.Id == ideaId);
            if (!ideaExists) return ApiResponse<bool>.FailResponse("Idea not found");

            var already = await _db.Saves.AnyAsync(s => s.IdeaId == ideaId && s.InvestorId == investorId);
            if (already) return ApiResponse<bool>.FailResponse("Idea already saved");

            _db.Saves.Add(new Save { IdeaId = ideaId, InvestorId = investorId });
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Idea saved successfully");
        }

      
        public async Task<ApiResponse<bool>> UnsaveIdeaAsync(int investorId, int ideaId)
        {
            var save = await _db.Saves.FirstOrDefaultAsync(s => s.IdeaId == ideaId && s.InvestorId == investorId);
            if (save == null) return ApiResponse<bool>.FailResponse("Save not found");

            _db.Saves.Remove(save);
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Idea unsaved successfully");
        }


        public async Task<ApiResponse<bool>> SendMessageAsync(MessageDto dto)
        {
           
            var fromExists = await _db.Users.AnyAsync(u => u.Id == dto.FromUserId);
            var toExists = await _db.Users.AnyAsync(u => u.Id == dto.ToUserId);
            if (!fromExists || !toExists) return ApiResponse<bool>.FailResponse("Invalid sender or receiver");

            var message = _mapper.Map<Message>(dto);
            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "Message sent successfully");
        }

        public async Task<ApiResponse<IEnumerable<MessageDto>>> GetMessagesAsync(int userId, int otherUserId)
        {
            var messages = await _db.Messages
                .AsNoTracking()
                .Where(m => (m.FromUserId == userId && m.ToUserId == otherUserId)
                         || (m.FromUserId == otherUserId && m.ToUserId == userId))
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            var result = messages.Select(m => new MessageDto
            {
                FromUserId = m.FromUserId,
                ToUserId = m.ToUserId,
                Content = m.Content
            }).ToList();

            return ApiResponse<IEnumerable<MessageDto>>.SuccessResponse(result, "Messages fetched successfully");
        }
    }
}
