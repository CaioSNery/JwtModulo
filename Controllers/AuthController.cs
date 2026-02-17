
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modulo.DTOs;
using Modulo.Services;

namespace Modulo.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly JwtService _jwtService;

        public AuthController(AuthService authService, JwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegistroDto dto)
        {
            await _authService.RegistroAsync(dto);
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authService.LoginAsync(dto);
            var token = _jwtService.GenerateToken(user);

            return Ok(new { token });
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword(TrocarSenhaDto dto)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            await _authService.ChangePasswordAsync(userId, dto);

            return Ok("Senha alterada com sucesso");
        }

        [HttpPost("request-reset")]
        public async Task<IActionResult> RequestReset(ResetDto dto)
        {
            var token = await _authService.GenerateResetTokenAsync(dto.Email);

            return Ok(new { token }); // simulação de envio por email
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetSenhaDto dto)
        {
            await _authService.ResetPasswordAsync(dto);

            return Ok("Senha redefinida com sucesso");
        }


    }

}