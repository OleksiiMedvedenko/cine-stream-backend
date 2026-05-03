using CineStreamBackend.Core.Services.AuthService.Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models.DtoModels.User;
using Models.JwtModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CineStreamBackend.Core.Services.AuthService
{
    public sealed class JwtProvider : IJwtProvider
    {
        JwtOptions _options;
        public JwtProvider(IOptions<JwtOptions> options)
        {
            _options = options.Value;
        }
        public Auth Generete(UserDto user)
        {
            var claims = new Claim[] {
                new (JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new (JwtRegisteredClaimNames.Iss, user.Email ?? ""),
                new (ClaimTypes.Name, user.FirstName + " " + user.LastName ?? ""),

            };

            var tokenLifetimeInHours = _options.TokenLifetimeInHours;
            DateTime? tokenExpirationDate = tokenLifetimeInHours == 0 ? null : DateTime.Now.AddHours(tokenLifetimeInHours);

            var token = new JwtSecurityToken(
                _options.Issuer,
                _options.Audiences.First(),
                claims,
                null,
                tokenExpirationDate,
                GetSigningCredentials());
            var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

            return new Auth() { Token = tokenValue };

        }
        private SigningCredentials GetSigningCredentials()
        {
            var key = Encoding.UTF8.GetBytes(_options.SecretKey);
            var secret = new SymmetricSecurityKey(key);

            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
    }
}
