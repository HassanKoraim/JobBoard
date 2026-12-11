using System.Security.Claims;
using JobBoard.Application.Interfaces;
using JobBoard.Application.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JobBoard.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
       
        private readonly IAuthService _authService;
        public AuthController( IAuthService authService)
        {
        
            _authService = authService;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest dto)
        {
            try
            {
                var response = await _authService.LoginAsync(dto);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout(RefreshTokenRequest dto)
        {
            var revoked = await _authService.LogoutAsync(dto);
            if(!revoked)
                return BadRequest(new { message = "Invalid or already revoked refresh token." });
            return Ok(new  { message = "Successfully logged out." });
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest dto)
        {
            try
            {
                var authResponse = await _authService.RefreshTokenAsync(dto);
                return Ok(authResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
           
        }
        
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var email = User.FindFirstValue(ClaimTypes.Email)
                ?? User.FindFirstValue(JwtRegisteredClaimNames.Email);
            if(string.IsNullOrWhiteSpace(email))
                return Unauthorized();
            try
            {
                var response = await _authService.Me(email);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
        
        // [HttpPost("Register")]
        // public async Task<IActionResult> Register(RegisterRequest? dto)
        // {
        //     if(dto == null)
        //     {
        //         return BadRequest("Invalid user data.");
        //     }
        //
        //     var result = _authService.RegisterAsync(dto);
        //     return Ok(result);
        // }
        
}