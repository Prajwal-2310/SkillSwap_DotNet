
using SkillSwap_Demo.DTOs.Auth;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);

        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);

        Task LogoutAsync();
    }
}
