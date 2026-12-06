using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JobBoard.Application.DTOs.Auth;
using JobBoard.Application.Interfaces;
using JobBoard.Domain.Entities;
using JobBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace JobBoard.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new();
    private readonly IConfiguration _configuration;
    
    public AuthService( ApplicationDbContext context,  IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }
    public Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        throw new NotImplementedException();
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await _context.Users.AnyAsync(u => u.Email == normalizedEmail))
        {
            throw new InvalidOperationException("Email is already registered.");
        }
        var role = await _context.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Name.ToString() == request.Role)
                   ?? throw new InvalidOperationException($"Role '{request.Role}' was not found.");
           User user = new User()
           {
                Id = Guid.NewGuid(),
                Email = normalizedEmail,
                Name = request.Name.Trim(),
           };
           user.Password = _passwordHasher.HashPassword(user, request.Password);
           user.UserRoles.Add(new UserRole()
           {
               Id = Guid.NewGuid(),
               UserId = user.Id,
               RoleId = role.Id
           });
           _context.Users.Add(user);
           await _context.SaveChangesAsync();
           var roleName = role.Name.ToString();
           var permissions = role.RolePermissions.Select(rp => rp.Permission.Name.ToString());
           var token = GenerateJwtToken(user, roleName, permissions);
           return new AuthResponse ( user.Id, user.Name, user.Email, roleName, token);
    }

    private string GenerateJwtToken(User user, string roleName, IEnumerable<string> permissions)
    {
        var jwtKey = _configuration["Jwt:Key"]
                     ?? throw new InvalidOperationException("Jwt:Key is missing from configuration.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new (JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new (JwtRegisteredClaimNames.Email, user.Email),
            new (ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, roleName)
        };
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    public Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        throw new NotImplementedException();
    }

    public Task<AuthResponse> LogoutAsync()
    {
        throw new NotImplementedException();
    }

    public Task<AuthResponse> Me(string email)
    {
        throw new NotImplementedException();
    }
}