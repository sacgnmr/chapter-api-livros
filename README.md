# API do Chapter

API de estudo para cadastrar, consultar, alterar e excluir livros. O projeto usa C# com ASP.NET Core 8, SQL Server e Swagger, com separação simples entre controllers, services e data.

## 1. Preparar o banco

O arquivo `db (2).sql` recebido cria um banco **SQL Server** (`Chapter`) e as tabelas `Livros` e `Usuarios`. Ele também cria um usuário de exemplo com senha `1234` em texto puro. Por segurança, o login desta API não aceita essa senha antiga: remova o usuário de exemplo e crie outro com senha protegida. Como o campo `Senha` foi criado como `VARCHAR(120)`, aumente seu tamanho para acomodar o hash PBKDF2:

No SSMS, execute o arquivo recebido e depois:

```sql
USE Chapter;
DELETE FROM Usuarios WHERE Email = 'email@sp.br';
ALTER TABLE Usuarios ALTER COLUMN Senha VARCHAR(255) NOT NULL;
```

O banco deve ter SQL Server configurado para permitir que o usuário da conexão crie e altere registros.

## 2. Configurar e iniciar

Edite `appsettings.json` e ajuste `ConnectionStrings:Chapter` para a sua instância. O valor padrão usa SQL Server local com autenticação do Windows. Para conexão com usuário e senha, use uma configuração adequada ao seu ambiente e não publique credenciais.

Troque `Jwt:Chave` por uma chave secreta aleatória de pelo menos 32 caracteres. Não use a chave de exemplo em um servidor público. No PowerShell, dentro da pasta `Chapter.Api`:

```powershell
$env:DOTNET_CLI_HOME = "$PWD/.dotnet"
dotnet restore
dotnet run
```

Abra o endereço HTTPS mostrado no terminal e acrescente `/swagger` para ver e experimentar as rotas. O Swagger aparece no ambiente Development.

## 3. Criar um usuário

Na pasta `Chapter.Api`, gere um hash para a senha (mínimo de 8 caracteres):

```powershell
dotnet run --project Tools/HashSenha -- "MinhaSenhaSegura123!"
```

Copie o texto `pbkdf2$...` produzido e insira o usuário no SQL Server:

```sql
USE Chapter;
INSERT INTO Usuarios (Email, Senha)
VALUES ('seu-email@exemplo.com', 'COLE_AQUI_O_HASH_PBKDF2');
```

Envie `POST /api/autenticacao/login` com `{ "email": "seu-email@exemplo.com", "senha": "MinhaSenhaSegura123!" }`. Copie o token da resposta para o botão **Authorize** do Swagger como `Bearer <token>`.

## Rotas

| Método | Rota | Acesso | Resultado |
| --- | --- | --- | --- |
| POST | `/api/autenticacao/login` | Público | 200 com token ou 401 |
| GET | `/api/livros` | Público | Lista de livros (200) |
| GET | `/api/livros/{id}` | Público | Livro (200) ou 404 |
| POST | `/api/livros` | Público | Cria livro (201) ou dados inválidos (400) |
| PUT | `/api/livros/{id}` | Público | Atualiza livro (204), não encontrado (404) ou dados inválidos (400) |
| DELETE | `/api/livros/{id}` | Requer token | Exclui livro (204), não encontrado (404) ou sem autenticação (401) |

O formato de entrada do livro é JSON:

```json
{
  "titulo": "O pequeno príncipe",
  "quantidadePaginas": 96,
  "disponivel": true
}
```

Campos seguem a tabela entregue: `Titulo` é obrigatório (até 150 caracteres), `QuantidadePaginas` e `Disponivel` são opcionais. O `PUT` substitui os três campos editáveis. Erros inesperados retornam uma mensagem genérica e são registrados no log do servidor.

## Pastas principais

- `Controllers`: recebe as requisições HTTP e devolve os códigos de resposta.
- `Services`: contém as regras da aplicação.
- `Data`: conversa com o SQL Server usando consultas parametrizadas.
- `Models`: dados e validações enviados e retornados pela API.
- `Middlewares`: resposta padronizada para erros inesperados.

## Publicar no GitHub

Crie um repositório público e envie a pasta `Chapter.Api`, sem incluir segredos, `bin` ou `obj`. A publicação precisa ser feita na sua conta; depois copie o link do repositório e envie no AVA.

> Nota: o enunciado menciona MySQL em um trecho, mas o SQL fornecido usa `IDENTITY`, `BIT` e `GO`, que são do SQL Server. Este exemplo acompanha o arquivo real. Também pede `PATCH`, mas os requisitos detalhados pedem `GET`, `POST`, `PUT` e `DELETE`; o projeto implementa esses métodos.
