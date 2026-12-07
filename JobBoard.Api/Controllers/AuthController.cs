using JobBoard.Application.Interfaces;
using JobBoard.Application.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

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