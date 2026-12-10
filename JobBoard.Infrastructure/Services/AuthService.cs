using System.ComponentModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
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
   public async Task<AuthResponse>? LoginAsync(LoginRequest? request)
{
    if (request is null)
        throw new ArgumentNullException(nameof(request));

    // 1. Check if user can login
    var user = await AuthenticateUserAsync(request.Email, request.Password);

    // 2. Load permissions & roles
    var (roleName, permissions) = await LoadUserRoleAndPermissionsAsync(user);

    // 3. Generate tokens
    return await BuildAuthResponseWithTokensAsync(user, roleName, permissions);
}

private async Task<User> AuthenticateUserAsync(string email, string password)
{
    var normalizedEmail = email.Trim().ToLowerInvariant();

    var user = await _context.Users
                   .Include(u => u.RefreshTokens)
                   .FirstOrDefaultAsync(u => u.Email == normalizedEmail)
               ?? throw new UnauthorizedAccessException("Invalid email or password.");

    var verification = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
    if (verification == PasswordVerificationResult.Failed)
    {
        throw new UnauthorizedAccessException("Invalid email or password.");
    }

    return user;
}

private async Task<(string RoleName, List<string> Permissions)> LoadUserRoleAndPermissionsAsync(User user)
{
    await _context.Entry(user)
        .Collection(u => u.UserRoles)
        .Query()
        .Include(ur => ur.Role)
            .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
        .LoadAsync();

    var userRole = user.UserRoles.FirstOrDefault()
                   ?? throw new InvalidOperationException("User Role not found.");

    var roleName = userRole.Role.Name.ToString();
    var permissions = userRole.Role.RolePermissions
        .Select(rp => rp.Permission.Name.ToString())
        .Distinct()
        .ToList();

    return (roleName, permissions);
}

private async Task<AuthResponse> BuildAuthResponseWithTokensAsync(
    User user,
    string roleName,
    List<string> permissions)
{
    var authResponse = new AuthResponse
    {
        UserId = user.Id,
        UserName = user.Name,
        Email = user.Email,
        Role = roleName,
        Permissions = permissions,
        IsAuthenticated = true,
        Token = GenerateJwtToken(user, roleName, permissions)
    };

    var activeRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
    if (activeRefreshToken is not null)
    {
        authResponse.RefreshToken = activeRefreshToken.Token;
        authResponse.RefreshTokenExpiration = activeRefreshToken.ExpiresOn;
    }
    else
    {
        var refreshToken = GenerateRefreshToken();
        authResponse.RefreshToken = refreshToken.Token;
        authResponse.RefreshTokenExpiration = refreshToken.ExpiresOn;
        user.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();
    }

    return authResponse;
}

    // public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    // {
    //     var normalizedEmail = request.Email.Trim().ToLowerInvariant();
    //     if (await _context.Users.AnyAsync(u => u.Email == normalizedEmail))
    //     {
    //         throw new InvalidOperationException("Email is already registered.");
    //     }
    //     var role = await _context.Roles
    //         .Include(r => r.RolePermissions)
    //         .ThenInclude(rp => rp.Permission)
    //         .FirstOrDefaultAsync(r => r.Name.ToString() == request.Role)
    //                ?? throw new InvalidOperationException($"Role '{request.Role}' was not found.");
    //        User user = new User()
    //        {
    //             Id = Guid.NewGuid(),
    //             Email = normalizedEmail,
    //             Name = request.Name.Trim(),
    //        };
    //        user.Password = _passwordHasher.HashPassword(user, request.Password);
    //        user.UserRoles.Add(new UserRole()
    //        {
    //            Id = Guid.NewGuid(),
    //            UserId = user.Id,
    //            RoleId = role.Id
    //        });
    //        _context.Users.Add(user);
    //        await _context.SaveChangesAsync();
    //        var roleName = role.Name.ToString();
    //        var permissions = role.RolePermissions.Select(rp => rp.Permission.Name.ToString());
    //        var token = GenerateJwtToken(user, roleName, permissions);
    //        return new AuthResponse ( user.Id, user.Name, user.Email, roleName, permissions,true,token);
    // }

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
        claims.AddRange(permissions
            .Distinct()
            .Select(p => new Claim("permission", p)));
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
            );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private RefreshToken GenerateRefreshToken()
    {
        var randomNumber = RandomNumberGenerator.GetBytes(32);

        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomNumber),
            ExpiresOn = DateTime.UtcNow.AddDays(10),
            CreatedAt = DateTime.UtcNow
        };
    }
    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var storedRefreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);
        if (storedRefreshToken is null || !storedRefreshToken.IsActive)
            throw new UnauthorizedAccessException("Invalid refresh token.");
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                     .ThenInclude(r => r.RolePermissions)
                         .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == storedRefreshToken.UserId)
                  ?? throw new UnauthorizedAccessException("User not found.");
        var userRole = user.UserRoles.FirstOrDefault() ?? throw new InvalidOperationException("User Role not found.");
        var roleName = userRole.Role.Name.ToString();
        var permissions = userRole.Role.RolePermissions
            .Select(p => p.Permission.Name.ToString()).ToList();
        var token = GenerateJwtToken(user, roleName, permissions);
        storedRefreshToken.RevokedOn = DateTime.UtcNow;
        var refreshToken = GenerateRefreshToken(); 
        user.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();
        return new AuthResponse()
        {
            UserId = user.Id,
            UserName = user.Name,
            Email = user.Email,
            Role = roleName,
            Permissions = permissions,
            IsAuthenticated = true,
            Token = token,
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiration = refreshToken.ExpiresOn
        };

    }


    public async Task<bool> LogoutAsync(RefreshTokenRequest request)
    {
        if(string.IsNullOrEmpty(request.RefreshToken))
            return false;
        var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken);
        if (storedToken is null || !storedToken.IsActive)
            return false;
        storedToken.RevokedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AuthResponse> Me(string email)
    {
        if (string.IsNullOrEmpty(email))
            throw new UnauthorizedAccessException("Email is missing from configuration.");
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _context.Users.AsNoTracking()
            .Include(u => u.UserRoles)
                 .ThenInclude(ur =>  ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                         .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail)
            ?? throw new UnauthorizedAccessException("User not found.");
        var userRole = user.UserRoles.FirstOrDefault() 
            ?? throw new InvalidOperationException("user Role not found.");
        var roleName = userRole.Role.Name.ToString();
        var permissions = userRole.Role.RolePermissions
            .Select(rp => rp.Permission.Name.ToString()).ToList();
        return new AuthResponse
        {
            UserId = user.Id,
            UserName = user.Name,
            Email = user.Email,
            Role = roleName,
            Permissions = permissions,
            IsAuthenticated = true
        };
    }
}