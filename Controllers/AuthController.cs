using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DSW_3P_PR03.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DSW_3P_PR03.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var usuarioDemo = configuration["AuthDemo:Username"] ?? "demo";
        var passwordDemo = configuration["AuthDemo:Password"];
        if (string.IsNullOrWhiteSpace(passwordDemo))
            throw new InvalidOperationException(
                "Falta AuthDemo:Password. Configúrala con dotnet user-secrets; consulta CONFIGURACION_LOCAL.md.");

        if (!string.Equals(request.Usuario, usuarioDemo, StringComparison.Ordinal) ||
            !string.Equals(request.Password, passwordDemo, StringComparison.Ordinal))
        {
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
        }

        var jwt = configuration.GetSection("Jwt");
        var key = Convert.FromBase64String(jwt["Key"]!);
        var issuer = jwt["Issuer"]!;
        var audience = jwt["Audience"]!;
        var expirationMinutes = jwt.GetValue<int>("ExpirationMinutes", 60);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, usuarioDemo),
            new Claim(ClaimTypes.Role, "Administrador")
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials);

        return Ok(new
        {
            access_token = new JwtSecurityTokenHandler().WriteToken(token),
            token_type = "Bearer",
            expires_in = expirationMinutes * 60
        });
    }
}