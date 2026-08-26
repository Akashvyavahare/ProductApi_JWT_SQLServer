using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using ProductApi_JWT_SQLServer.Models;
namespace ProductApi_JWT_SQLServer.Services;
public class JwtService(IConfiguration config)
{
    public string CreateToken(User user)
    {
        var jwt=config.GetSection("Jwt"); var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds=new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims=new[] { new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()), new Claim(ClaimTypes.Name,user.Username), new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()) };
        var token=new JwtSecurityToken(jwt["Issuer"],jwt["Audience"],claims,expires:DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiresInMinutes"]!)),signingCredentials:creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
