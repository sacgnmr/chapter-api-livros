using Chapter.Api.Services;

if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Uso: dotnet run --project Tools/HashSenha -- <senha>");
    return 1;
}

Console.WriteLine(HashSenha.Criar(args[0]));
return 0;
