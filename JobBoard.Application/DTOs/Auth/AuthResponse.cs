namespace JobBoard.Application.DTOs.Auth;

public record AuthResponse
(
     Guid UserId ,
     string Name,
     string Email,
     string Role ,
     IEnumerable<string> Permissions ,
     string Token
);