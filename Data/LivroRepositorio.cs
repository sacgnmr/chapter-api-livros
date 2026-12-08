using Chapter.Api.Models;
using Microsoft.Data.SqlClient;

namespace Chapter.Api.Data;

public sealed class LivroRepositorio(SqlConexao fabrica) : ILivroRepositorio
{
    private SqlConnection NovaConexao() => new(fabrica.ConnectionString);

    public async Task<IReadOnlyList<Livro>> ListarAsync(CancellationToken cancelamento)
    {
        const string sql = "SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros ORDER BY Id";
        await using var conexao = NovaConexao();
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand(sql, conexao);
        await using var leitor = await comando.ExecuteReaderAsync(cancelamento);
        var livros = new List<Livro>();
        while (await leitor.ReadAsync(cancelamento)) livros.Add(LerLivro(leitor));
        return livros;
    }

    public async Task<Livro?> BuscarAsync(int id, CancellationToken cancelamento)
    {
        const string sql = "SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros WHERE Id = @Id";
        await using var conexao = NovaConexao();
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand(sql, conexao);
        comando.Parameters.AddWithValue("@Id", id);
        await using var leitor = await comando.ExecuteReaderAsync(cancelamento);
        return await leitor.ReadAsync(cancelamento) ? LerLivro(leitor) : null;
    }

    public async Task<int> CriarAsync(EntradaLivro entrada, CancellationToken cancelamento)
    {
        const string sql = "INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel) OUTPUT INSERTED.Id VALUES (@Titulo, @Paginas, @Disponivel)";
        await using var conexao = NovaConexao();
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand(sql, conexao);
        AdicionarDados(comando, entrada);
        return (int)(await comando.ExecuteScalarAsync(cancelamento))!;
    }

    public async Task AtualizarAsync(int id, EntradaLivro entrada, CancellationToken cancelamento)
    {
        const string sql = "UPDATE Livros SET Titulo = @Titulo, QuantidadePaginas = @Paginas, Disponivel = @Disponivel WHERE Id = @Id";
        await using var conexao = NovaConexao();
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand(sql, conexao);
        AdicionarDados(comando, entrada);
        comando.Parameters.AddWithValue("@Id", id);
        await comando.ExecuteNonQueryAsync(cancelamento);
    }

    public async Task<bool> ExcluirAsync(int id, CancellationToken cancelamento)
    {
        await using var conexao = NovaConexao();
        await conexao.OpenAsync(cancelamento);
        await using var comando = new SqlCommand("DELETE FROM Livros WHERE Id = @Id", conexao);
        comando.Parameters.AddWithValue("@Id", id);
        return await comando.ExecuteNonQueryAsync(cancelamento) > 0;
    }

    private static void AdicionarDados(SqlCommand comando, EntradaLivro entrada)
    {
        comando.Parameters.AddWithValue("@Titulo", entrada.Titulo.Trim());
        comando.Parameters.AddWithValue("@Paginas", (object?)entrada.QuantidadePaginas ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Disponivel", (object?)entrada.Disponivel ?? DBNull.Value);
    }

    private static Livro LerLivro(SqlDataReader leitor) => new()
    {
        Id = leitor.GetInt32(0), Titulo = leitor.GetString(1),
        QuantidadePaginas = leitor.IsDBNull(2) ? null : leitor.GetInt32(2),
        Disponivel = leitor.IsDBNull(3) ? null : leitor.GetBoolean(3)
    };
}
