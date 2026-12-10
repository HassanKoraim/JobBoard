using System.Text.Json.Serialization;

namespace JobBoard.Application.DTOs.Auth;

public class AuthResponse
{
     public Guid UserId {get; set;}
     public string UserName  {get; set;}
     public string Email  {get; set;}
     public string Role {get; set;}
     public IEnumerable<string> Permissions  {get; set;}
     public bool IsAuthenticated  {get; set;}
     public string Token  {get; set;}
     
     [JsonIgnore]
     public string? RefreshToken { get; set; }
     public DateTime RefreshTokenExpiration { get; set; }

     }