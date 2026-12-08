using Chapter.Api.Models;
using Microsoft.Data.SqlClient;

namespace Chapter.Api.Data;

public sealed class UsuarioRepositorio(SqlConexao fabrica) : IUsuarioRepositorio
{
    public async Task<Usuario?> BuscarPorEmailAsync(string email, CancellationToken cancelamento)
    {
        const string sql = "SELECT Id, Email, Senha FROM Usuarios WHERE Email = @Email";
        await using var conexao = new SqlConnection(fabrica.ConnectionString);
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@Email", email);
        await using var leitor = await comando.ExecuteReaderAsync(cancelamento);
        if (!await leitor.ReadAsync(cancelamento)) return null;
        return new Usuario { Id = leitor.GetInt32(0), Email = leitor.GetString(1), Senha = leitor.GetString(2) };
    }
}
