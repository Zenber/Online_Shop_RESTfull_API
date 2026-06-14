using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Online_Shop_RESTfull_API.DTOs;
using Online_Shop_RESTfull_API.Model;
using Online_Shop_RESTfull_API.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Online_Shop_RESTfull_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly AuthService _authService;


        // Підключаємо базу даних через конструктор (Dependency Injection)
        public AuthController(AuthService authService)
        {
            _authService = authService;
            
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginDTO data)
        {

            var token = await _authService.LoginAsync(data);

            return Ok(token);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO data)
        {
            

            await _authService.RegisterAsync(data);

            return Ok("Registration successful");
        }


        [Authorize]
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("JWT works 🔥");
        }
    }
}
