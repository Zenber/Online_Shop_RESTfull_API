using Microsoft.IdentityModel.Tokens;
using Online_Shop_RESTfull_API.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Online_Shop_RESTfull_API.Services
{

    public class JwtService
    {
        private readonly string securCey;

        public JwtService(IConfiguration configuration)
        {
            securCey = Environment.GetEnvironmentVariable("JWT_KEY_TECK_GEAR") ?? throw new InvalidOperationException("JWT key is not configured.");
        }

        internal string GenerateToken(User user)
        {
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Email, user.UserEmail),
                    new Claim(ClaimTypes.Role, user.Role)
                };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securCey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "my-app",
                audience: "my-api",
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;
           
        }


    }
}
