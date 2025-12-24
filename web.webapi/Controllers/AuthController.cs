using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using webproje.application.Interface;

namespace webproje;


[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthController (IAuthService authService , IConfiguration configuration)
    {
        _authService = authService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public IActionResult Login( User Login)
    {
        var User = _authService.ValidateUser(Login.Name, Login.Password);
        if (User == null)
        {
            return Unauthorized("email ve şifreniz hayalı");

        }
        var Token = GenerateToken(User);
        return Ok(Token);
    }

    private string GenerateToken( User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Name)
        };

        var Key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["JWT:Key"])
        );

        var creds = new SigningCredentials (Key , SecurityAlgorithms.HmacSha256);

        var Token = new JwtSecurityToken (
            issuer : _configuration["JWT:Issuer"],
            audience: _configuration["JWT:Audience"],
            claims : claims,
            expires : DateTime.Now.AddMinutes(1),
            signingCredentials : creds
        );
        return new JwtSecurityTokenHandler().WriteToken(Token);
    }

    [HttpGet("get")]
    public IActionResult Get()
    {
        string apiUrl = "https://api.konya.bel.tr/api/Employees/GetAll";

        var data = HttpClient.
    }
}
