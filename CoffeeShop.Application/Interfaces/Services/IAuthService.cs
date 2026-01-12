
using CoffeeShop.Application.DTOs;

namespace CoffeeShop.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto dto);
        Task<string> RegisterAsync(RegisterRequestDto dto);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task<string> ConfirmEmailAsync(string token, string email);
        Task<bool> LogoutAsync(Guid userId);

    }
}
