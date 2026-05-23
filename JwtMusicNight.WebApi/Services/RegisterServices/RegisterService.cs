
using JwtMusicNight.WebApi.Dtos;
using JwtMusicNight.WebApi.Entities;
using JwtMusicNight.WebApi.Services.RegisterServices;
using Microsoft.AspNetCore.Identity;

namespace JwtMusic.WebApi.Services.RegisterService
{
    public class RegisterService : IRegisterService
    {
        private readonly UserManager<AppUser> _userManager;

        public RegisterService(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            AppUser user = new AppUser()
            {
                Name = registerDto.Name,
                Surname = registerDto.Surname,
                Email = registerDto.Email,
                UserName = registerDto.Username
            };
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            return result.Succeeded;
        }
    }
}