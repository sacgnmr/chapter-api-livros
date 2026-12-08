using System.ComponentModel.DataAnnotations;

namespace Chapter.Api.Models;

public sealed class EntradaLogin
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Senha { get; set; } = string.Empty;
}
