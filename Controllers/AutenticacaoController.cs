using Chapter.Api.Data;
using Chapter.Api.Models;
using Chapter.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
[Produces("application/json")]
public sealed class AutenticacaoController(IUsuarioRepositorio usuarios, TokenServico tokens) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(RespostaLogin), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RespostaLogin>> Login([FromBody] EntradaLogin entrada, CancellationToken cancelamento)
    {
        var usuario = await usuarios.BuscarPorEmailAsync(entrada.Email.Trim(), cancelamento);
        if (usuario is null || !VerificarSenha(usuario.Senha, entrada.Senha))
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        return Ok(tokens.Criar(usuario));
    }

    private static bool VerificarSenha(string armazenada, string recebida)
    {
        if (armazenada.StartsWith("pbkdf2$", StringComparison.Ordinal))
        {
            var partes = armazenada.Split('$');
            if (partes.Length != 4) return false;
            try { return HashSenha.Verificar(recebida, partes[1], partes[2], partes[3]); }
            catch (FormatException) { return false; }
        }
        return false;
    }
}
