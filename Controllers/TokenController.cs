using AuthenticationSampleApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationSampleApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly BusContext _con;
        private readonly SymmetricSecurityKey _key;

        public TokenController(IConfiguration configuration, BusContext con)
        {
            _con = con;
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["TokenKey"]!));
        }

      
        private string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.FullName!),
                new Claim(ClaimTypes.Role, user.Role),
            };

            var cred = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);

            var tokenDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(2),
                SigningCredentials = cred
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var myToken = tokenHandler.CreateToken(tokenDescription);

            return tokenHandler.WriteToken(myToken);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Post(User userData)
        {
            if (userData == null || string.IsNullOrEmpty(userData.Email) ||
                string.IsNullOrEmpty(userData.Password) || string.IsNullOrEmpty(userData.Role))
            {
                return BadRequest("Invalid request data");
            }

            var user = await GetUser(userData.Email, userData.Password, userData.Role);

            if (user == null)
            {
                return Unauthorized("Invalid credentials");
            }

            var token = GenerateToken(user);
            return Ok(new { token });
        }

        private async Task<User?> GetUser(string email, string password, string role)
        {
            return await _con.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password && u.Role == role);
        }
    }
}
