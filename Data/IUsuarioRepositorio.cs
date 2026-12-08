using Chapter.Api.Models;

namespace Chapter.Api.Data;

public interface IUsuarioRepositorio
{
    Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancelamento);
}
