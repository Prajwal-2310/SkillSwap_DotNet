using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.Auth;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IAuthService
    {
        //Register a new User
        Task<IdentityResult> RegisterAsync(RegisterUserDto dto);

        //Login an Esiting User
        Task<bool> LoginAsync(LoginViewModel loginModel);

        ////Logout an user
        Task LogoutAsync();
    }
}
