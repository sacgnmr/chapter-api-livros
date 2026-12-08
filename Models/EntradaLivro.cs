using System.ComponentModel.DataAnnotations;

namespace Chapter.Api.Models;

public sealed class EntradaLivro
{
    [Required, StringLength(150, MinimumLength = 1)]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, 100000)]
    public int? QuantidadePaginas { get; set; }

    public bool? Disponivel { get; set; }
}
