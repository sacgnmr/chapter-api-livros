using Chapter.Api.Models;
using Chapter.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.Api.Controllers;

[ApiController]
[Route("api/livros")]
[Produces("application/json")]
public sealed class LivrosController(LivroServico servico) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Livro>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Livro>>> Listar(CancellationToken cancelamento) =>
        Ok(await servico.ListarAsync(cancelamento));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Livro>> Buscar(int id, CancellationToken cancelamento)
    {
        var livro = await servico.BuscarAsync(id, cancelamento);
        return livro is null ? NotFound(new { mensagem = "Livro não encontrado." }) : Ok(livro);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Livro>> Criar([FromBody] EntradaLivro entrada, CancellationToken cancelamento)
    {
        var id = await servico.CriarAsync(entrada, cancelamento);
        var criado = new Livro { Id = id, Titulo = entrada.Titulo.Trim(), QuantidadePaginas = entrada.QuantidadePaginas, Disponivel = entrada.Disponivel };
        return CreatedAtAction(nameof(Buscar), new { id }, criado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] EntradaLivro entrada, CancellationToken cancelamento) =>
        await servico.AtualizarAsync(id, entrada, cancelamento)
            ? NoContent()
            : NotFound(new { mensagem = "Livro não encontrado." });

    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id, CancellationToken cancelamento) =>
        await servico.ExcluirAsync(id, cancelamento)
            ? NoContent()
            : NotFound(new { mensagem = "Livro não encontrado." });
}
