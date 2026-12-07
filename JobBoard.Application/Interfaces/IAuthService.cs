using JobBoard.Application.DTOs.Auth;

namespace JobBoard.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse>? LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken);
    Task<AuthResponse> LogoutAsync();
    Task<AuthResponse> Me(string email);
}