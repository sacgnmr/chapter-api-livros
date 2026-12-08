using System.Security.Cryptography;

namespace Chapter.Api.Services;

public static class HashSenha
{
    public static string Criar(string senha)
    {
        const int iteracoes = 210000;
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, 32);
        return $"pbkdf2${iteracoes}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verificar(string senha, string iteracoesTexto, string saltTexto, string hashTexto)
    {
        if (!int.TryParse(iteracoesTexto, out var iteracoes) || iteracoes < 100000 || iteracoes > 1000000) return false;
        var salt = Convert.FromBase64String(saltTexto);
        var esperado = Convert.FromBase64String(hashTexto);
        var real = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, esperado.Length);
        return CryptographicOperations.FixedTimeEquals(real, esperado);
    }
}
