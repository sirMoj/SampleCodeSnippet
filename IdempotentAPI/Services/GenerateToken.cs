using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace SampleCodeSnippet.IdempotentAPI.Services {
    internal class GenerateToken {
        private readonly IConfiguration _config;

        public GenerateToken(IConfiguration config) {
            _config = config;
        }

        public string Generatetoken(string user) {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokendescriptor = new SecurityTokenDescriptor {
                SigningCredentials = credentials,
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _config["JWT:issuer"],
                Audience = _config["JWT:audience"],
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.Name,user),
                    new Claim(ClaimTypes.Role,"Admin")
                })
            };
            var tokenhandler = new JsonWebTokenHandler();
            return tokenhandler.CreateToken(tokendescriptor);
        }
    }
}
}
