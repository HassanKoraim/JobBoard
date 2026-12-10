using JobBoard.Application.DTOs.Auth;

namespace JobBoard.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse>? LoginAsync(LoginRequest request);
    // Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task<bool> LogoutAsync(RefreshTokenRequest request);
    Task<AuthResponse> Me(string email);
}