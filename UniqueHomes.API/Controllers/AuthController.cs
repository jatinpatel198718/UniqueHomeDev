using Microsoft.AspNetCore.Mvc;
using UniqueHomes.Application.DTO;
using UniqueHomes.Application.Service;

namespace UniqueHomes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequestDTO request)
        {
            var result =
                await _authService.LoginAsync(request);

            if (result == null)
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }
    }
}
