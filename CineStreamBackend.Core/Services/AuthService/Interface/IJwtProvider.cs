using Models.DtoModels.User;
using Models.JwtModels;

namespace CineStreamBackend.Core.Services.AuthService.Interface
{
    public interface IJwtProvider
    {
        Auth Generete(UserDto user);
    }
}
