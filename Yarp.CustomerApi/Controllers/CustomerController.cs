using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Yarp.CustomerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    [HttpGet("login")]
    public IActionResult Login([FromQuery] string role = "user")
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "fatih"),
            new("role", role),
            new(ClaimTypes.Role, role),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            "super-gizli-key-1234567890654563"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "yourapp",   
            audience: "yourappusers",   
            claims: claims,
            expires: DateTime.Now.AddMinutes(3),
            signingCredentials: creds);

        var tokenEnd = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(tokenEnd);
    }
}