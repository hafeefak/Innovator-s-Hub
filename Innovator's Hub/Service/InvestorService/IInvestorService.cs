using Innovator_s_Hub.DTOs;
using InnovatorsHub.Dto;

namespace Innovator_s_Hub.Services
{
    public interface IInvestorService
    {
        // Ideas
        Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetAllIdeasAsync(int investorId);
        Task<ApiResponse<InvestorIdeaDto>> GetIdeaByIdAsync(int investorId, int ideaId);
        Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetLikedIdeasAsync(int investorId);
        Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> GetSavedIdeasAsync(int investorId);
        Task<ApiResponse<IEnumerable<InvestorIdeaDto>>> SearchIdeasByCategoryAsync(int investorId, string category);

        // Like/Unlike
        Task<ApiResponse<bool>> LikeIdeaAsync(int investorId, int ideaId);
        Task<ApiResponse<bool>> UnlikeIdeaAsync(int investorId, int ideaId);

        // Save/Unsave
        Task<ApiResponse<bool>> SaveIdeaAsync(int investorId, int ideaId);
        Task<ApiResponse<bool>> UnsaveIdeaAsync(int investorId, int ideaId);

        // Messaging
        Task<ApiResponse<bool>> SendMessageAsync(MessageDto dto);
        Task<ApiResponse<IEnumerable<MessageDto>>> GetMessagesAsync(int userId, int otherUserId);
    }
}
