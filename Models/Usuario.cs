namespace Chapter.Api.Models;

public sealed class Usuario
{
    public int Id { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Senha { get; init; } = string.Empty;
}
