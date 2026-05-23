using JwtMusicNight.WebApi.Dtos;
using JwtMusicNight.WebApi.Services.RegisterServices;
using Microsoft.AspNetCore.Mvc;

namespace JwtMusicNight.WebApi.Controllers
{
    [Route("api/[Controller")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _registerService;
        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(RegisterDto registerDto)
        {
            await _registerService.RegisterAsync(registerDto);
            return Ok("Başarlı");
        }

    }
}
