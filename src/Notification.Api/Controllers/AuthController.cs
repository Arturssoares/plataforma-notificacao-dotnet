using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Notification.Api.Contratos;

namespace Notification.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _cfg;
    public AuthController(IConfiguration cfg) => _cfg = cfg;

    [HttpPost("token")]
    public IActionResult Token([FromBody] TokenRequisicao req)
    {
        if (string.IsNullOrWhiteSpace(req.Usuario) || req.Senha != "123")
            return Unauthorized(new { mensagem = "Credenciais inválidas (demo: senha=123)" });

        var issuer = _cfg["Jwt:Issuer"] ?? "Notification";
        var audience = _cfg["Jwt:Audience"] ?? "Notification";
        var key = _cfg["Jwt:Key"] ?? "chave_super_secreta";

        var claims = new[] { new Claim(ClaimTypes.Name, req.Usuario) };
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(issuer, audience, claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        return Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}
