using JwtMusicNight.WebApi.Dtos;

namespace JwtMusicNight.WebApi.Services.RegisterServices
{
    public interface IRegisterService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
    }
}
