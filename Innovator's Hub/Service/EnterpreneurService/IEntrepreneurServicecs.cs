using Innovator_s_Hub.DTOs;

namespace Innovator_s_Hub.Services
{
    public interface IEntrepreneurService
    {
        Task<IdeaResponseDto> CreateIdeaAsync(int entrepreneurId, IdeaCreateDto dto);
        Task<IEnumerable<IdeaResponseDto>> GetIdeasAsync(int entrepreneurId);
        Task<IdeaResponseDto?> GetIdeaByIdAsync(int entrepreneurId, int ideaId);
        Task<IdeaResponseDto?> UpdateIdeaAsync(int entrepreneurId, int ideaId, IdeaCreateDto dto);
        Task<bool> DeleteIdeaAsync(int entrepreneurId, int ideaId);
    }
}
