using Innovator_s_Hub.DTOs;

namespace Innovator_s_Hub.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(UserRegisterDto dto);
        Task<UserResponseDto> LoginAsync(UserLoginDto dto);
    }
}
