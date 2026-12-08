using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Chapter.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.Api.Services;

public sealed class TokenServico(IConfiguration config)
{
    public RespostaLogin Criar(Usuario usuario)
    {
        var expira = DateTime.UtcNow.AddHours(2);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Chave"]!));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()), new Claim(ClaimTypes.Email, usuario.Email) };
        var token = new JwtSecurityToken(config["Jwt:Emissor"], config["Jwt:Publico"], claims,
            expires: expira, signingCredentials: credenciais);
        return new RespostaLogin(new JwtSecurityTokenHandler().WriteToken(token), expira);
    }
}
