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

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest? dto)
        {
            if(dto == null)
            {
                return BadRequest("Invalid user data.");
            }

            var result = _authService.RegisterAsync(dto);
            return Ok(result);
        }
}