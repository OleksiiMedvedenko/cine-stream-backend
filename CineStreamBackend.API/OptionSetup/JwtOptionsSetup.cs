using Microsoft.Extensions.Options;
using Models.JwtModels;

namespace CineStreamBackend.API.OptionSetup
{
    public class JwtOptionsSetup : IConfigureOptions<JwtOptions>
    {
        private readonly IConfiguration _configuration;
        private const string jwtSectionName = "Jwt";
        private const string authenticationSectionName = "Authentication";
        private const string schemesSectionName = "Schemes";

        public JwtOptionsSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void Configure(JwtOptions options)
        {
            _configuration
                .GetSection(authenticationSectionName)
                .GetSection(schemesSectionName)
                .GetSection(jwtSectionName)
                .Bind(options);
        }
    }
}
