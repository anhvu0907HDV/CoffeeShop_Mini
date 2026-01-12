using CoffeeShop.Application.DTOs;
using CoffeeShop.Application.Interfaces.Services;
using CoffeeShop.Domain.Entities;
using CoffeeShop.Domain.Enums;
using CoffeeShop.Domain.Exceptions;
using CoffeeShop.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CoffeeShop.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtService _jwtService;
        private readonly IRedisService _redisService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;

        public AuthService(UserManager<ApplicationUser> userManager, JwtService jwtService, IRedisService redisService, IEmailService emailService, IConfiguration configuration)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _redisService = redisService;
            _emailService = emailService;
            _config = configuration;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                throw BusinessErrors.BadRequest("Invalid email or password.");

            var accessToken = await _jwtService.GenerateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            var refreshToken = Guid.NewGuid().ToString();
            try
            {
                await _redisService.SetAsync(
                $"refresh-token:{user.Id}",
                refreshToken,
                TimeSpan.FromDays(7)
            );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Set refresh token failed: {ex.Message}");
                throw BusinessErrors.General("Login failed due to server error.");
            }

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                TokenType = "Bearer",
                ExpiresIn = 60 * 60,
                User = new UserInfoDto
                {
                    Id = user.Id.ToString(),
                    Email = user.Email ?? "",
                    FullName = $"{user.FullName}",
                    Roles = roles.ToList()
                }
            };
        }

        public async Task<string> RegisterAsync(RegisterRequestDto dto)
        {
            var exists = await _userManager.FindByEmailAsync(dto.Email);
            if (exists != null) throw BusinessErrors.BadRequest("Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) throw BusinessErrors.General("User registration failed.");

            await _userManager.AddToRoleAsync(user, UserRole.VIEWER.ToString());

            // generate email confirmation token (optionally send email)
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var confirmUrl = $"{_config["AppSettings:FrontendUrl"]}/api/auth/confirm-email?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

            await _emailService.SendEmailTemplateAsync(
                user.Email!,
                "Confirm your account",
                "ConfirmEmailTemplate.html",
                new Dictionary<string, string>
                {
                    { "FullName", $"{user.FullName}" },
                    { "ConfirmLink", confirmUrl }
                }
            );
            return token;
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) throw BusinessErrors.UserNotFound();

            var savedToken = await _redisService.GetAsync<string>($"refresh-token:{user.Id}");
            if (savedToken == null || savedToken != dto.RefreshToken) throw BusinessErrors.RefreshTokenNotFound(user.Id);

            var newAccessToken = await _jwtService.GenerateToken(user);

            var newRefreshToken = Guid.NewGuid().ToString();

            await _redisService.SetAsync(
                $"refresh-token:{user.Id}",
                newRefreshToken,
                TimeSpan.FromDays(7)
            );

            var roles = await _userManager.GetRolesAsync(user);

            return new LoginResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                TokenType = "Bearer",
                ExpiresIn = 60 * 60,
                User = new UserInfoDto
                {
                    Id = user.Id.ToString(),
                    Email = user.Email ?? "",
                    FullName = $"{user.FullName}",
                    Roles = roles.ToList()
                }
            };
        }


        public async Task<string> ConfirmEmailAsync(string token, string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) throw BusinessErrors.UserNotFound();

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded) throw BusinessErrors.EmailConfirmFailed();

            return "Email confirmed.";
        }
        public async Task<bool> LogoutAsync(Guid userId)
        {
            string refreshTokenKey = $"refresh-token:{userId}";
            Console.WriteLine($"[LOGOUT] Try remove key: CoffeeShop_refresh-token:{userId}");
            await _redisService.RemoveAsync(refreshTokenKey);
            return true;
        }

    }
}
