using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Dtos;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }
        
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("Password cannot be empty.");
            }

            var token = await authService.RegisterAsync(request);

            if (token == null)
            {
                return BadRequest("User already exists.");
            }

            return Ok(new { message = "Successfully registered.", token = token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDto request)
        {
            var token = await authService.LoginAsync(request);

            if (token == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            return Ok(new { message = "Successfully login.", token = token});
        }
    }
}
