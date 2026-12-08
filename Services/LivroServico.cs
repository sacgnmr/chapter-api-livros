using Chapter.Api.Data;
using Chapter.Api.Models;

namespace Chapter.Api.Services;

public sealed class LivroServico(ILivroRepositorio repositorio)
{
    public Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken cancelamento) => repositorio.ListarAsync(cancelamento);
    public Task<Livro?> BuscarAsync(int id, CancellationToken cancelamento) => repositorio.BuscarAsync(id, cancelamento);
    public Task<int> CriarAsync(EntradaLivro entrada, CancellationToken cancelamento) => repositorio.CriarAsync(entrada, cancelamento);

    public async Task<bool> AtualizarAsync(int id, EntradaLivro entrada, CancellationToken cancelamento)
    {
        if (await repositorio.BuscarAsync(id, cancelamento) is null) return false;
        await repositorio.AtualizarAsync(id, entrada, cancelamento);
        return true;
    }

    public Task<bool> ExcluirAsync(int id, CancellationToken cancelamento) => repositorio.ExcluirAsync(id, cancelamento);
}
