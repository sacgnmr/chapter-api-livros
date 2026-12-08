using Chapter.Api.Models;

namespace Chapter.Api.Data;

public interface ILivroRepositorio
{
    Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken cancelamento);
    Task<Livro?> BuscarAsync(int id, CancellationToken cancelamento);
    Task<int> CriarAsync(EntradaLivro entrada, CancellationToken cancelamento);
    Task AtualizarAsync(int id, EntradaLivro entrada, CancellationToken cancelamento);
    Task<bool> ExcluirAsync(int id, CancellationToken cancelamento);
}
