namespace Chapter.Api.Data;

public sealed class SqlConexao(IConfiguration config)
{
    public string ConnectionString => config.GetConnectionString("Chapter")
        ?? throw new InvalidOperationException("Configure a connection string Chapter.");
}
